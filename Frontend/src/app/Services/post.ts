
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Post,
  CreatePostDto,
  AddCommentDto
} from '../Models/post';

@Injectable({
  providedIn: 'root'
})
export class PostService {

  private apiUrl = 'https://localhost:7250/api/Post';

  constructor(private http: HttpClient) {}

  viewAllPosts(): Observable<Post[]> {
  return this.http.get<Post[]>(
    `${this.apiUrl}/view-all-posts`
  );
}

  // Create a post
  createPost(dto: CreatePostDto): Observable<Post> {
    return this.http.post<Post>(
      `${this.apiUrl}/add-post`,
      dto
    );
  }

  // Get posts by user ID
  getPostsByUserId(userId: number): Observable<Post[]> {
    return this.http.get<Post[]>(
      `${this.apiUrl}/get-post-byUserId`,
      {
        params: { userId: userId.toString() }
      }
    );
  }

  // Get a post by ID
  getPostById(postId: number): Observable<Post> {
    return this.http.post<Post>(
      `${this.apiUrl}/get-post-byId`,
      null,
      {
        params: { id: postId.toString() }
      }
    );
  }

  // Like a post
  likePost(postId: number): Observable<void> {
    return this.http.post<void>(
      `${this.apiUrl}/like-post`,
      null,
      {
        params: { postId: postId.toString() }
      }
    );
  }

  addComment(postId: number, dto: AddCommentDto): Observable<void> {
    return this.http.post<void>(
      `${this.apiUrl}/comment`,
      dto,
      {
        params: { postId: postId.toString() }
      }
    );
  }
}
