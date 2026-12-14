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

namespace TencentCloud.Workbuddyenterprise.V20260709.Models
{
    using System.Collections.Generic;

    public class CapabilityBlock : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>块类型：text / image / video，其他取值拒绝</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>文字块正文；Type=text 时必填，最多 2000 字符，不得携带 URL/Poster</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// <p>Url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>图片替代文本 / 视频标题，最多 120 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alt")]
        public string Alt{ get; set; }

        /// <summary>
        /// <p>视频封面；Type=video 时 URL 与 Poster 至少一个，只有 Poster 表示仅封面预览</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Poster")]
        public string Poster{ get; set; }

        /// <summary>
        /// <p>视频时长（秒），仅展示用，0 表示未知，不能为负</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationSeconds")]
        public long? DurationSeconds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Alt", this.Alt);
            this.SetParamSimple(map, prefix + "Poster", this.Poster);
            this.SetParamSimple(map, prefix + "DurationSeconds", this.DurationSeconds);
        }
    }
}

