
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { MessageService } from '../../Services/message';
import { Auth } from '../../Services/auth';
import { ViewMessageDto, SendMessageDto } from '../../Models/messages';

interface ChatMessage extends ViewMessageDto {
  localId: string;
  status: 'sending' | 'sent';
}

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chat.html',
  styleUrl: './chat.css'
})
export class Chat implements OnInit {

  receiverId: number | null = null;
  content = '';

  messages: ChatMessage[] = [];

  currentUserId: number | null = null;

  loading = false;
  sending = false;
  errorMessage = '';

  constructor(
    private messageService: MessageService,
    public auth: Auth,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.currentUserId = this.auth.getUserId();
    this.loadMessages();
  }

  loadMessages(): void {

    this.loading = true;

    this.messageService.readMyMessages().subscribe({

      next: (response) => {

        this.messages = response.map((message, index) => ({
          ...message,
          localId: `server-${index}-${message.senderId}`,
          status: 'sent' as const
        }));

        this.loading = false;
      },

      error: (error) => {
        console.error(error);
        this.errorMessage = 'Unable to load messages.';
        this.loading = false;
      }

    });
  }

  sendMessage(): void {

    if (!this.receiverId || this.receiverId <= 0) {
      this.errorMessage = 'Enter a valid receiver ID.';
      return;
    }

    if (!this.content.trim()) {
      return;
    }

    const messageContent = this.content.trim();

    const dto: SendMessageDto = {
      receiverId: this.receiverId,
      content: messageContent
    };

    const temporaryMessage: ChatMessage = {
      senderId: this.currentUserId ?? 0,
      content: messageContent,
      localId: crypto.randomUUID(),
      status: 'sending'
    };

    // Immediately display the message
    this.messages = [...this.messages, temporaryMessage];

    this.content = '';
    this.errorMessage = '';

    this.sending = true;

    this.messageService.sendMessage(dto).subscribe({

      next: () => {

        this.messages = this.messages.map(message =>
          message.localId === temporaryMessage.localId
            ? { ...message, status: 'sent' }
            : message
        );

        this.sending = false;

      },

      error: (error) => {

        console.error('Message sending failed:', error);

        // Remove failed optimistic message
        this.messages = this.messages.filter(
          message => message.localId !== temporaryMessage.localId
        );

        this.content = messageContent;
        this.errorMessage = 'Message failed to send. Please try again.';

        this.sending = false;

      }

    });
  }

  logout(): void {
    this.auth.logout();
  }

  isMyMessage(message: ChatMessage): boolean {
    return message.senderId === this.currentUserId;
  }
}
