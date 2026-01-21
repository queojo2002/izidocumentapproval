import { Rate, message } from "antd";
import React, { useEffect, useState } from "react";
import { useUpdateTaskManagementScaleMutation } from "~/API/services/TaskManagement.service";
interface TaskRatingProps {
  taskId: string;
  initialRating?: number;
}

const TaskRating: React.FC<TaskRatingProps> = ({ taskId, initialRating }) => {
  const [rating, setRating] = useState(initialRating || 0);
  const [loading, setLoading] = useState(false);
  const [updateTaskManagementScale] = useUpdateTaskManagementScaleMutation();
  useEffect(() => {
    setRating(initialRating || 0);
  }, [initialRating]);
  const handleChange = async (value: number) => {
    setRating(value);
    setLoading(true);

    try {
      await updateTaskManagementScale({
        TaskManagement: {
          id: taskId,
          scale: value
        }
      }).unwrap();
    } catch (error) {
      message.error("Cập nhật thất bại, thử lại!");
      setRating(initialRating || 0);
    } finally {
      setLoading(false);
    }
  };

  return <Rate allowHalf value={rating} onChange={handleChange} disabled={loading} />;
};

export default TaskRating;
