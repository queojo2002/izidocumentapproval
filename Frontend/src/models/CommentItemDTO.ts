export interface CommentItemDTO {
  id: string;
  itemId: string;
  parentId: string | null;
  author: string | null;
  authorId: string | null;
  avatar?: string | null;
  content: string;
  likes: number | 0;
  isLiked: boolean;
  replies: CommentItemDTO[];
  createdAt: string;
}
