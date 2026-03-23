import { useMutation, useQueryClient } from "@tanstack/react-query";

import { uploadFile } from "../api/filesApi";
import { filesQueryKey } from "./useFiles";

export const useUploadFile = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: uploadFile,
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: filesQueryKey });
    },
  });
};
