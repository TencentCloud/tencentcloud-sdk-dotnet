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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWLLMHealthCheckSetting : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>检查失败阈值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckFailThreshold")]
        public ulong? HealthCheckFailThreshold{ get; set; }

        /// <summary>
        /// <p>检查间隔</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckIntervalSecond")]
        public ulong? HealthCheckIntervalSecond{ get; set; }

        /// <summary>
        /// <p>检查恢复阈值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckRecoverThreshold")]
        public ulong? HealthCheckRecoverThreshold{ get; set; }

        /// <summary>
        /// <p>检查超时时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckTimeout")]
        public ulong? HealthCheckTimeout{ get; set; }

        /// <summary>
        /// <p>检查路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckPath")]
        public string HealthCheckPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HealthCheckFailThreshold", this.HealthCheckFailThreshold);
            this.SetParamSimple(map, prefix + "HealthCheckIntervalSecond", this.HealthCheckIntervalSecond);
            this.SetParamSimple(map, prefix + "HealthCheckRecoverThreshold", this.HealthCheckRecoverThreshold);
            this.SetParamSimple(map, prefix + "HealthCheckTimeout", this.HealthCheckTimeout);
            this.SetParamSimple(map, prefix + "HealthCheckPath", this.HealthCheckPath);
        }
    }
}

