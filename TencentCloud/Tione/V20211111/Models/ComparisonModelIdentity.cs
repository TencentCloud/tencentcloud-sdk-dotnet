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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ComparisonModelIdentity : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 供应商名称，取基线中保存的快照，不读取配置管理中的模型当前值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupplierName")]
        public string SupplierName{ get; set; }

        /// <summary>
        /// 模型名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// 模型版本，历史基线为空时按空值参与匹配，不与非空值合并
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// 模型卡型，历史基线为空时按空值参与匹配，不与非空值合并
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUType")]
        public string GPUType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SupplierName", this.SupplierName);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "GPUType", this.GPUType);
        }
    }
}

