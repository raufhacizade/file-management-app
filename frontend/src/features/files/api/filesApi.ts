import { buildApiUrl } from "../../../shared/lib/config";
import type { DownloadedFile, FileItem } from "../types/file.types";

interface ProblemDetails {
  title?: string;
  detail?: string;
}

const getProblemMessage = async (response: Response): Promise<string> => {
  try {
    const problem = (await response.json()) as ProblemDetails;
    return problem.detail ?? problem.title ?? `Request failed with status ${response.status}.`;
  } catch {
    return `Request failed with status ${response.status}.`;
  }
};

const requestJson = async <T>(input: RequestInfo | URL, init?: RequestInit): Promise<T> => {
  const response = await fetch(input, init);

  if (!response.ok) {
    throw new Error(await getProblemMessage(response));
  }

  return (await response.json()) as T;
};

export const listFiles = async (): Promise<FileItem[]> =>
  requestJson<FileItem[]>(buildApiUrl("/api/files"));

export const uploadFile = async (file: File): Promise<FileItem> => {
  const body = new FormData();
  body.append("file", file);

  return requestJson<FileItem>(buildApiUrl("/api/files"), {
    method: "POST",
    body,
  });
};

const getFilenameFromHeader = (value: string | null, fallbackName: string): string => {
  if (!value) {
    return fallbackName;
  }

  const utf8NameMatch = value.match(/filename\*=UTF-8''([^;]+)/i);
  if (utf8NameMatch?.[1]) {
    return decodeURIComponent(utf8NameMatch[1]);
  }

  const basicNameMatch = value.match(/filename="?([^";]+)"?/i);
  if (basicNameMatch?.[1]) {
    return basicNameMatch[1];
  }

  return fallbackName;
};

export const downloadFile = async (name: string): Promise<DownloadedFile> => {
  const response = await fetch(buildApiUrl(`/api/files/${encodeURIComponent(name)}`));

  if (!response.ok) {
    throw new Error(await getProblemMessage(response));
  }

  const blob = await response.blob();
  const fileName = getFilenameFromHeader(response.headers.get("content-disposition"), name);

  return { blob, fileName };
};

export const deleteFile = async (name: string): Promise<void> => {
  const response = await fetch(buildApiUrl(`/api/files/${encodeURIComponent(name)}`), {
    method: "DELETE",
  });

  if (!response.ok) {
    throw new Error(await getProblemMessage(response));
  }
};
