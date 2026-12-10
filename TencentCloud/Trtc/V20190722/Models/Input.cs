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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class Input : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>直播拉流地址</p><p>入参限制：字符长度小于2048</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>显式协议</p><p>枚举值：</p><ul><li>rtmp： rtmp协议</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// <p>声网拉流进房参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgoraParam")]
        public AgoraParam AgoraParam{ get; set; }

        /// <summary>
        /// <p>网易云信(NERTC)频道拉流参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeteaseParam")]
        public NeteaseParam NeteaseParam{ get; set; }

        /// <summary>
        /// <p>火山(Volc)房间拉流参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolcParam")]
        public VolcParam VolcParam{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamObj(map, prefix + "AgoraParam.", this.AgoraParam);
            this.SetParamObj(map, prefix + "NeteaseParam.", this.NeteaseParam);
            this.SetParamObj(map, prefix + "VolcParam.", this.VolcParam);
        }
    }
}

