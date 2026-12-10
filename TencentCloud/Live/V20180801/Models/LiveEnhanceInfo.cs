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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class LiveEnhanceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public string Time{ get; set; }

        /// <summary>
        /// 计费时长，单位分钟。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public long? Duration{ get; set; }

        /// <summary>
        /// 帧率。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public string Fps{ get; set; }

        /// <summary>
        /// 分辨率。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }

        /// <summary>
        /// 增强服务类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "Fps", this.Fps);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
            this.SetParamSimple(map, prefix + "Type", this.Type);
        }
    }
}

