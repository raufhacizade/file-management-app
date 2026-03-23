import { useMutation, useQueryClient } from "@tanstack/react-query";

import { deleteFile } from "../api/filesApi";
import { filesQueryKey } from "./useFiles";

export const useDeleteFile = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: deleteFile,
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: filesQueryKey });
    },
  });
};
