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
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class ModelWatermarks : AbstractModel
    {
        
        /// <summary>
        /// <p>BYOK模型的对外名称</p><p>BYOK模型的对外名称也即用户请求访问的模型名称。仅支持生文模型。</p>
        /// </summary>
        [JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>指定名称的BYOK模型的各优先级水位配置</p><p>需满足0 &lt; W(2) ≤ W(1) ≤ W(0) ≤ 100，即更高优先级的水位配置必须大于等于低一级优先级的水位配置。</p>
        /// </summary>
        [JsonProperty("Watermarks")]
        public Watermarks[] Watermarks{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamArrayObj(map, prefix + "Watermarks.", this.Watermarks);
        }
    }
}

