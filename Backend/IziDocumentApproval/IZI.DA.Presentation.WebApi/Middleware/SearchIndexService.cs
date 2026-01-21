using IZI.DA.Application.Dto.DTOs;
using Lucene.Net.Analysis.Standard;
using Lucene.Net.Documents;
using Lucene.Net.Index;
using Lucene.Net.Store;
using Lucene.Net.Util;
using Directory = System.IO.Directory;

namespace IZI.DA.Application.Implement.Services
{
    public class SearchIndexService
    {
        private readonly string _indexPath = "lucene-index";

        public void BuildIndex(IEnumerable<SearchIndexItemDTO> items)
        {
            if (!Directory.Exists(_indexPath))
                Directory.CreateDirectory(_indexPath);

            var dir = FSDirectory.Open(new DirectoryInfo(_indexPath));
            var analyzer = new StandardAnalyzer(LuceneVersion.LUCENE_48);

            var config = new IndexWriterConfig(LuceneVersion.LUCENE_48, analyzer)
            {
                OpenMode = OpenMode.CREATE
            };

            using var writer = new IndexWriter(dir, config);

            foreach (var item in items)
            {
                var doc = new Document
            {
                new StringField("id", item.Id.ToString() ?? "", Field.Store.YES),
                new StringField("module", item.Module ?? "", Field.Store.YES),
                new TextField("title", item.Title ?? "", Field.Store.YES),
                new TextField("content", item.Contents ?? "", Field.Store.YES),
                new TextField("extra", item.Extra ?? "", Field.Store.YES),
                new StringField("path", item.Path ?? "", Field.Store.YES)
            };

                writer.AddDocument(doc);
            }

            writer.Commit();
        }
    }

}
