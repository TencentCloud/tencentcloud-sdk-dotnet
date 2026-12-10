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

    public class TranscodeTaskNum : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 时间点。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public string Time{ get; set; }

        /// <summary>
        /// 码率。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodeRate")]
        public ulong? CodeRate{ get; set; }

        /// <summary>
        /// 任务数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Num")]
        public ulong? Num{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "CodeRate", this.CodeRate);
            this.SetParamSimple(map, prefix + "Num", this.Num);
        }
    }
}

