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

namespace TencentCloud.Hai.V20230812.Models
{
    using System.Collections.Generic;

    public class ProbeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>存活探针</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LivenessProbe")]
        public ProbeConfig LivenessProbe{ get; set; }

        /// <summary>
        /// <p>就绪探针</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadinessProbe")]
        public ProbeConfig ReadinessProbe{ get; set; }

        /// <summary>
        /// <p>启动探针</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartupProbe")]
        public ProbeConfig StartupProbe{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "LivenessProbe.", this.LivenessProbe);
            this.SetParamObj(map, prefix + "ReadinessProbe.", this.ReadinessProbe);
            this.SetParamObj(map, prefix + "StartupProbe.", this.StartupProbe);
        }
    }
}

