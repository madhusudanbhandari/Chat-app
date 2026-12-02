
export interface SendMessageDto {
  receiverId: number;
  content: string;
}

export interface ViewMessageDto {
  senderId: number;
  content: string;
}
