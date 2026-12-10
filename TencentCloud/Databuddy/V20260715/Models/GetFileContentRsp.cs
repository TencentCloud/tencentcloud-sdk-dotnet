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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class GetFileContentRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文件ID；按 FilePath 查询时回显解析结果，便于调用方缓存
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// 文件名，不含路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// 文件全路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilePath")]
        public string FilePath{ get; set; }

        /// <summary>
        /// 文件类型，参考 ListEntityTypeMetas 返回值为准
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// 文件大小，字节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSize")]
        public string FileSize{ get; set; }

        /// <summary>
        /// 文件内容，base64 编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// 内容编码方式，当前固定 base64
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentEncoding")]
        public string ContentEncoding{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "FilePath", this.FilePath);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "FileSize", this.FileSize);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "ContentEncoding", this.ContentEncoding);
        }
    }
}

