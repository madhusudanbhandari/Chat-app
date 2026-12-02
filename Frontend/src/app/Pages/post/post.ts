
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { PostService } from '../../Services/post';
import { Auth } from '../../Services/auth';
import { CreatePostDto, Post } from '../../Models/post';

import { finalize } from 'rxjs';

@Component({
  selector: 'app-posts',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './post.html',
  styleUrl: './post.css'
})
export class Posts implements OnInit {

  posts: Post[] = [];

  content = '';
  imageUrl = '';

  loading = false;
  creating = false;
  errorMessage = '';

  constructor(
    private postService: PostService,
    private authService: Auth,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    this.currentUserName =
    this.authService.getUserName() || 'User';

  

    console.log('Posts component initialized');

    console.log(
      'Authenticated:',
      this.authService.isLoggedIn()
    );

    console.log(
      'Token available:',
      !!this.authService.getToken()
    );

    this.loadPosts();
  }

  loadPosts(): void {

    console.log('Loading posts...');

    this.loading = true;
    this.errorMessage = '';

    this.postService.viewAllPosts()
      .pipe(
        finalize(() => {
          this.loading = false;

          console.log('Loading finished');

          this.cdr.detectChanges();
        })
      )
      .subscribe({

        next: (data) => {

          this.posts = Array.isArray(data) ? data : [];

          console.log('Posts received:', this.posts);
          console.log('Post count:', this.posts.length);

          this.cdr.detectChanges();
        },

        error: (error) => {

          console.error('Error loading posts:', error);

          this.errorMessage = 'Unable to load posts.';

          this.cdr.detectChanges();
        }

      });
  }

  createPost(): void {

    if (!this.content.trim()) {
      return;
    }

    const dto: CreatePostDto = {
      content: this.content.trim(),
      imageUrl: this.imageUrl.trim()
    };

    this.creating = true;

    this.postService.createPost(dto).subscribe({

      next: () => {

        this.content = '';
        this.imageUrl = '';
        this.creating = false;

        this.loadPosts();

        this.cdr.detectChanges();
      },

      error: (error) => {

        console.error('Error creating post:', error);

        this.creating = false;

        this.cdr.detectChanges();
      }

    });
  }

  likePost(postId: number): void {

    this.postService.likePost(postId).subscribe({

      next: () => {
        this.loadPosts();
      },

      error: (error) => {
        console.error('Error liking post:', error);
      }

    });
  }

  logout(): void {
    this.authService.logout();
  }

  currentUserName = 'User';

  getInitial(): string {
    return this.currentUserName.charAt(0).toUpperCase() || 'U';
  }

}
