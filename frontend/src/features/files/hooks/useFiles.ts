import { useQuery } from "@tanstack/react-query";

import { listFiles } from "../api/filesApi";

export const filesQueryKey = ["files"] as const;

export const useFiles = () =>
  useQuery({
    queryKey: filesQueryKey,
    queryFn: listFiles,
  });
