import axios from "axios";
import type { IAssistantApi } from "./IAssistantApi";

export const AssistantApi: IAssistantApi = {
  async QuestionAsk(userInput: string): Promise<string> {
    try {
      const res = await axios.post<string>(
        "http://localhost:8453/api/Assistant",
        {
          userInput: userInput,
        },
      );

      return res.data;
    } catch (error) {
      if (axios.isAxiosError(error)) {
        alert("Greksa u API: " + error.message);
        return "Greksa u API: " + error.message;
      }

      return "";
    }
  },
};
