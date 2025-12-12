import React, { useEffect, useState } from "react";
import teacherStudentMarkingService from '../Services/teacherStudentMarking';

const StudentFinalMarkingTable = () => {
  const [groupedData, setGroupedData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetchGroupedMarkings();
  }, []);

  const fetchGroupedMarkings = async () => {
    try {
      setLoading(true);
      const data = await teacherStudentMarkingService.getAllGroupedMarkings();
      const groupedStudent = groupByStudent(data);
      const grouped = objectToArray(groupedStudent);
      setGroupedData(grouped);
      setError(null);
    } catch (error) {
      console.error("Error fetching grouped markings:", error);
      setError("Failed to load data. Please try again.");
    } finally {
      setLoading(false);
    }
  };

  function groupByStudent(data) {
    return data.reduce((acc, curr) => {
      const { studentId, markedBy, feedbackDetails } = curr;
      if (!acc[studentId]) {
        acc[studentId] = [];
      }
      acc[studentId].push({ markedBy, feedbackDetails });
      return acc;
    }, {});
  }

  function objectToArray(data) {
    return Object.keys(data).map(studentId => ({
      studentId,
      feedback: data[studentId]
    }));
  }

  const getUniqueRubrics = () => {
    const rubrics = new Set();
    groupedData.forEach((studentGroup) => {
      studentGroup.feedback.forEach((entry) => {
        if (entry.feedbackDetails && Array.isArray(entry.feedbackDetails)) {
          entry.feedbackDetails.forEach((fd) => {
            if (fd.rubricName) rubrics.add(fd.rubricName);
          });
        }
      });
    });
    return Array.from(rubrics);
  };

  const calculateTotal = (feedbackDetails) => {
    if (!feedbackDetails || !Array.isArray(feedbackDetails)) return 0;
    return feedbackDetails.reduce((sum, fd) => sum + (fd.score || 0), 0);
  };

  const calculateFinalMarks = (peerMarks, teacherMarks) => {
    const peerWeight = 0.4;
    const teacherWeight = 0.6;

    // Ensure we have numbers
    const peer = Number(peerMarks) || 0;
    const teacher = Number(teacherMarks) || 0;

    return (peer * peerWeight) + (teacher * teacherWeight);
  };

  if (loading) return <div>Loading...</div>;
  if (error) return <div className="alert alert-danger">{error}</div>;

  return (
    <div className="container mt-4">
      {groupedData.length > 0 ? (
        groupedData.map((studentGroup, idx) => {
          const { studentId, feedback } = studentGroup;

          if (!feedback || feedback.length === 0) {
            return (
              <div key={idx}>
                <h4>No feedback for {studentId}</h4>
              </div>
            );
          }

          const teacherFeedback = feedback.filter(f => !f.markedBy.startsWith('AIS-Student'));
          const peerFeedback = feedback.filter(f => f.markedBy.startsWith('AIS-Student'));

          const teacherMarks = teacherFeedback.length > 0
            ? teacherFeedback.reduce((sum, entry) => sum + calculateTotal(entry.feedbackDetails), 0) / teacherFeedback.length
            : 0;

          const peerMarks = peerFeedback.length > 0
            ? peerFeedback.reduce((sum, entry) => sum + calculateTotal(entry.feedbackDetails), 0) / peerFeedback.length
            : 0;

          const finalMarks = calculateFinalMarks(peerMarks, teacherMarks);
          const uniqueRubrics = getUniqueRubrics();

          return (
            <div key={idx} className="mb-5">
              <h4>Student Name: {studentId}</h4>
              <table className="table table-bordered table-striped">
                <thead className="thead-dark">
                  <tr>
                    <th>Marked By</th>
                    {uniqueRubrics.map((rubric, index) => (
                      <th key={index}>{rubric}</th>
                    ))}
                    <th>Total</th>
                  </tr>
                </thead>
                <tbody>
                  {feedback.map((entry, feedbackIdx) => (
                    <tr key={feedbackIdx}>
                      <td>{entry.markedBy}</td>
                      {uniqueRubrics.map((rubric, index) => {
                        const feedbackItem = entry.feedbackDetails?.find(fd => fd.rubricName === rubric);
                        return <td key={index}>{feedbackItem ? feedbackItem.score : 0}</td>;
                      })}
                      <td>{calculateTotal(entry.feedbackDetails)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>

              <div className="mt-3">
                <h5>Final Marks (60% teacher + 40% peer): <strong>{finalMarks.toFixed(2)}</strong></h5>
                <p>Teacher Average: {teacherMarks.toFixed(2)} (from {teacherFeedback.length} evaluation(s))</p>
                <p>Peer Average: {peerMarks.toFixed(2)} (from {peerFeedback.length} evaluation(s))</p>
              </div>
            </div>
          );
        })
      ) : (
        <p>No Markings Found</p>
      )}
    </div>
  );
};

export default StudentFinalMarkingTable;