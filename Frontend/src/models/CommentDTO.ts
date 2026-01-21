export interface CommentDTO {
  id: string;
  parentId: string | null;
  itemId: string;
  userId: string;
  content: string;
  isDeleted: boolean | false;
  createdAt: string;
  updatedAt: string;
}

export interface EditCommentDTO {
  id: string;
  content: string;
}

export interface CreateCommentDTO {
  itemId: string;
  parentId: string | null;
  content: string;
}
