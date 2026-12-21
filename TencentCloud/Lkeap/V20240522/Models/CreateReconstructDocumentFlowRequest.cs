/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Lkeap.V20240522.Models
{
    using System.Collections.Generic;

    public class CreateReconstructDocumentFlowRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>文件类型。<strong>支持的文件类型：</strong>- <code>WPS、PDF</code>、<code>DOC</code>、<code>DOCX</code>、<code>XLS</code>、<code>XLSX</code>、<code>PPT</code>、<code>PPTX</code>、<code>MD</code>、<code>TXT</code>、<code>PNG</code>、<code>JPG</code>、<code>JPEG</code>、<code>CSV</code>、<code>HTML</code>、<code>EPUB</code>、<code>BMP</code>、<code>GIF</code>、<code>WEBP</code>、<code>HEIC</code>、<code>TIFF</code>、<code>HEIF</code> <strong>支持的文件大小：</strong> - <code>PDF</code> 最大300M - <code>WPS</code>、<code>DOCX</code>、<code>DOC</code>、<code>PPT</code>、<code>PPTX</code> 最大 200M - <code>TXT</code>、<code>MD</code> 最大10M - 其他 最大20M</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// <p>说明：文件的 URL 地址。<br>备注：文件存储于腾讯云的 URL 可保障更高的下载速度和稳定性，建议文件存储于腾讯云。 非腾讯云存储的 URL 速度和稳定性可能受一定影响。<br>参考：<a href="https://cloud.tencent.com/document/product/436/7749">腾讯云COS文档</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileUrl")]
        public string FileUrl{ get; set; }

        /// <summary>
        /// <p>文件的 Base64 值。<br>支持的文件类型： PNG、JPG、JPEG、PDF、GIF、BMP、TIFF<br>支持的文件大小：所下载文件经Base64编码后不超过 8M。文件下载时间不超过 3 秒。<br>支持的图片像素：单边介于20-10000px之间。<br>文件的 FileUrl、FileBase64 必须提供一个，如果都提供，只使用 FileUrl。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileBase64")]
        public string FileBase64{ get; set; }

        /// <summary>
        /// <p>说明：文档的起始页码。<br>备注：当传入文件是PDF、PDF、PPT、PPTX、DOC类型时，用来指定识别的起始页码，识别的页码包含当前值。<br>默认值：无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileStartPageNumber")]
        public long? FileStartPageNumber{ get; set; }

        /// <summary>
        /// <p>说明：文档的结束页码。<br>备注：当传入文件是PDF、PDF、PPT、PPTX、DOC类型时，用来指定识别的结束页码，识别的页码包含当前值。<br>默认值：无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileEndPageNumber")]
        public long? FileEndPageNumber{ get; set; }

        /// <summary>
        /// <p>说明：创建文档解析任务配置信息。<br>备注：可设置结果的返回格式<br>默认值：无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public CreateReconstructDocumentFlowConfig Config{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "FileUrl", this.FileUrl);
            this.SetParamSimple(map, prefix + "FileBase64", this.FileBase64);
            this.SetParamSimple(map, prefix + "FileStartPageNumber", this.FileStartPageNumber);
            this.SetParamSimple(map, prefix + "FileEndPageNumber", this.FileEndPageNumber);
            this.SetParamObj(map, prefix + "Config.", this.Config);
        }
    }
}

