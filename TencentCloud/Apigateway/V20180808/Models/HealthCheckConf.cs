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

namespace TencentCloud.Apigateway.V20180808.Models
{
    using System.Collections.Generic;

    public class HealthCheckConf : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否开启健康检查。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsHealthCheck")]
        public bool? IsHealthCheck{ get; set; }

        /// <summary>
        /// 健康检查阈值。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestVolumeThreshold")]
        public long? RequestVolumeThreshold{ get; set; }

        /// <summary>
        /// 窗口大小。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SleepWindowInMilliseconds")]
        public long? SleepWindowInMilliseconds{ get; set; }

        /// <summary>
        /// 阈值百分比。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorThresholdPercentage")]
        public long? ErrorThresholdPercentage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsHealthCheck", this.IsHealthCheck);
            this.SetParamSimple(map, prefix + "RequestVolumeThreshold", this.RequestVolumeThreshold);
            this.SetParamSimple(map, prefix + "SleepWindowInMilliseconds", this.SleepWindowInMilliseconds);
            this.SetParamSimple(map, prefix + "ErrorThresholdPercentage", this.ErrorThresholdPercentage);
        }
    }
}

