namespace AuraDock.UseCases.Storage.Analysis;

public static class FileCategories
{
    private static readonly Dictionary<string, FileCategory> Extensions = new (FileCategory Category, string Extensions)[]
        {
            (FileCategory.Videos, ".mp4 .mkv .mov .avi .webm .wmv .m4v .flv .mpg .mpeg"),
            (FileCategory.Images, ".jpg .jpeg .png .gif .webp .bmp .heic .avif .tif .tiff .svg .psd .raw .cr2 .nef .arw .dng .ico"),
            (FileCategory.Audio, ".mp3 .wav .flac .ogg .m4a .aac .wma .opus .mid"),
            (FileCategory.Documents, ".pdf .doc .docx .xls .xlsx .ppt .pptx .txt .md .csv .odt .epub .rtf"),
            (FileCategory.Archives, ".zip .rar .7z .tar .gz .xz .bz2 .tgz .cab .iso .msi .msix .appx"),
            (FileCategory.Programs, ".exe .dll .sys .pak .bin .dat .so .node .asar .msp .ucas .utoc .wad .casc .bundle .assets .resource .forge"),
            (FileCategory.Code, ".js .ts .tsx .jsx .mjs .cjs .map .json .cs .py .java .go .rs .cpp .h .html .css .scss .vue .lua .php .sql .xml .yml .yaml .pyc .pdb .nupkg .jar .pack"),
            (FileCategory.Disks, ".vhdx .vhd .vmdk .vdi .qcow2 .img")
        }
        .SelectMany(group => group.Extensions.Split(' ').Select(extension => (extension, group.Category)))
        .ToDictionary(pair => pair.extension, pair => pair.Category, StringComparer.OrdinalIgnoreCase);

    public static FileCategory Find(string extension) => Extensions.GetValueOrDefault(extension, FileCategory.Other);
}
