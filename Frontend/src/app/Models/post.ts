
export interface Post {
  id: number;
  content: string;
  imageUrl: string;
  userId: number;
  user?: PostUser | null;
  likes: Like[];
  comments: Comment[];
  userName:string;
}

export interface PostUser {
  id: number;
  name: string;
  profile?: {
    fullName?: string;
    photo?: string;
  } | null;
}

export interface Like {
  id: number;
  likedBy: number;
  user?: PostUser | null;
  postId: number;
}

export interface Comment {
  id: number;
  comment: string;
  commenterId: number;
  user?: PostUser | null;
  postId: number;
}

export interface CreatePostDto {
  content: string;
  imageUrl: string;
}

export interface AddCommentDto {
  comment: string;
}
