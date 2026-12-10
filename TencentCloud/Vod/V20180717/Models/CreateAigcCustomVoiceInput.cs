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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class CreateAigcCustomVoiceInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>音色名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceName")]
        public string VoiceName{ get; set; }

        /// <summary>
        /// <p>音色数据文件获取链接。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceUrl")]
        public string VoiceUrl{ get; set; }

        /// <summary>
        /// <p>历史作品 ID，可通过引用历史作品提供音频素材。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoId")]
        public string VideoId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VoiceName", this.VoiceName);
            this.SetParamSimple(map, prefix + "VoiceUrl", this.VoiceUrl);
            this.SetParamSimple(map, prefix + "VideoId", this.VideoId);
        }
    }
}

