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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class SubtitleResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>字幕文件语言</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Language")]
        public string Language{ get; set; }

        /// <summary>
        /// <p>处理是否成功</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>字幕文件路径。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>字幕压制视频路径。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleEmbedPath")]
        public string SubtitleEmbedPath{ get; set; }

        /// <summary>
        /// <p>字幕文件FileId。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleFileId")]
        public string SubtitleFileId{ get; set; }

        /// <summary>
        /// <p>字幕压制视频FileId。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleEmbedFileId")]
        public string SubtitleEmbedFileId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Language", this.Language);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "SubtitleEmbedPath", this.SubtitleEmbedPath);
            this.SetParamSimple(map, prefix + "SubtitleFileId", this.SubtitleFileId);
            this.SetParamSimple(map, prefix + "SubtitleEmbedFileId", this.SubtitleEmbedFileId);
        }
    }
}

