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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class QoSConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开启QoS功能</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>实例级别的业务默认优先级</p><p>取值范围：[0, 2]</p><p>默认值：0</p><p>优先级数值越小，优先级越高。例如0即对应P0优先级。支持3档优先级配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultPriority")]
        public ulong? DefaultPriority{ get; set; }

        /// <summary>
        /// <p>实例绑定生文模型的各优先级水位配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelWatermarks")]
        public ModelWatermarks[] ModelWatermarks{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "DefaultPriority", this.DefaultPriority);
            this.SetParamArrayObj(map, prefix + "ModelWatermarks.", this.ModelWatermarks);
        }
    }
}

