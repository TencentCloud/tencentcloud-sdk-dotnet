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

    public class ModifyAsrHotwordsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 热词库 id 
        /// 如果热词库是临时热词：Name 和 Content 至少填一个 
        /// 如果热词库是文件热词：Name、FileContent 和 FileName 至少填一个 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HotwordsId")]
        public string HotwordsId{ get; set; }

        /// <summary>
        /// 热词库名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 热词库文本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// 热词库文件的 base64 的内容，Type 为 1 必选
        /// 
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileContent")]
        public string FileContent{ get; set; }

        /// <summary>
        /// 热词文件上传时的文件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HotwordsId", this.HotwordsId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "FileContent", this.FileContent);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
        }
    }
}

