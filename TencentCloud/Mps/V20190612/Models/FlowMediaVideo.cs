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

    public class FlowMediaVideo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 帧率。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public long? Fps{ get; set; }

        /// <summary>
        /// 码率，单位是bps。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rate")]
        public long? Rate{ get; set; }

        /// <summary>
        /// 视频Pid。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pid")]
        public long? Pid{ get; set; }

        /// <summary>
        /// 标志同一次推流。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Fps", this.Fps);
            this.SetParamSimple(map, prefix + "Rate", this.Rate);
            this.SetParamSimple(map, prefix + "Pid", this.Pid);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
        }
    }
}

