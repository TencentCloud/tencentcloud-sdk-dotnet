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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class OperationDurationUpdated : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 维护周期，表示周一到周日，可取值[0, 6]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Periods")]
        public ulong?[] Periods{ get; set; }

        /// <summary>
        /// 维护开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeStart")]
        public string TimeStart{ get; set; }

        /// <summary>
        /// 维护结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeEnd")]
        public string TimeEnd{ get; set; }

        /// <summary>
        /// 时区，以UTC形式表示
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeZone")]
        public string TimeZone{ get; set; }

        /// <summary>
        /// ES集群ID数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MoreInstances")]
        public string[] MoreInstances{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Periods.", this.Periods);
            this.SetParamSimple(map, prefix + "TimeStart", this.TimeStart);
            this.SetParamSimple(map, prefix + "TimeEnd", this.TimeEnd);
            this.SetParamSimple(map, prefix + "TimeZone", this.TimeZone);
            this.SetParamArraySimple(map, prefix + "MoreInstances.", this.MoreInstances);
        }
    }
}

