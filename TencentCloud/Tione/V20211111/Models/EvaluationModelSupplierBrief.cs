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

    public class EvaluationModelSupplierBrief : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 供应商 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupplierId")]
        public string SupplierId{ get; set; }

        /// <summary>
        /// 供应商名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 供应商服务地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URL")]
        public string URL{ get; set; }

        /// <summary>
        /// 调用对话补全的 Path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathSuffix")]
        public string PathSuffix{ get; set; }

        /// <summary>
        /// 供应商负责人列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdministratorList")]
        public UserBriefInfo[] AdministratorList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SupplierId", this.SupplierId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "URL", this.URL);
            this.SetParamSimple(map, prefix + "PathSuffix", this.PathSuffix);
            this.SetParamArrayObj(map, prefix + "AdministratorList.", this.AdministratorList);
        }
    }
}

