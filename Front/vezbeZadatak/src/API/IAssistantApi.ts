export interface IAssistantApi {
  QuestionAsk(userInput: string): Promise<string>;
}
