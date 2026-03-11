using Azure.Storage.Blobs;
using System;
using System.Text;

namespace ResearchETL {
	public class AzureConnector
	{
		private readonly string _azureConnectionString;
		private readonly string _blobContainer;
		private readonly string _blobName;

		public AzureConnector()
		{
			_azureConnectionString = Environment.GetEnvironmentVariable("AZURE_BLOB_CONNECTION_STRING");
			_blobContainer = Environment.GetEnvironmentVariable("BLOB_CONTAINER");
			//_blobName = Environment.GetEnvironmentVariable("BLOB_NAME");
		}

		public async Task<string> DownloadArticleTextFileAsync(string blobName)
		{
			BlobClient blobClient = new BlobClient(_azureConnectionString, _blobContainer, blobName);

			using MemoryStream memoryBuffer = new MemoryStream();
			await blobClient.DownloadToAsync(memoryBuffer);

			Console.WriteLine("Downloaded.");

			return Encoding.UTF8.GetString(memoryBuffer.ToArray());
		}
	}
}
