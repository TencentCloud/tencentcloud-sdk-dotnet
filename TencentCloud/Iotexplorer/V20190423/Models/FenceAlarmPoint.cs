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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class FenceAlarmPoint : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 围栏告警时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmTime")]
        public long? AlarmTime{ get; set; }

        /// <summary>
        /// 围栏告警位置的经度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Longitude")]
        public float? Longitude{ get; set; }

        /// <summary>
        /// 围栏告警位置的纬度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Latitude")]
        public float? Latitude{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AlarmTime", this.AlarmTime);
            this.SetParamSimple(map, prefix + "Longitude", this.Longitude);
            this.SetParamSimple(map, prefix + "Latitude", this.Latitude);
        }
    }
}

