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

    public class DescribeLLMAPIConnectivityRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// <p>评测第三方url及鉴权信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThirdPartyAPIInfo")]
        public ThirdPartyAPIInfo ThirdPartyAPIInfo{ get; set; }

        /// <summary>
        /// <p>评测时所需推理参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferParam")]
        public string InferParam{ get; set; }

        /// <summary>
        /// <p>模型名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// 配置管理模式的供应商 ID；与 ModelInfoId 同时填写，后端读取保存的鉴权信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupplierId")]
        public string SupplierId{ get; set; }

        /// <summary>
        /// 配置管理模式的模型 ID；与 SupplierId 同时填写
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelInfoId")]
        public string ModelInfoId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamObj(map, prefix + "ThirdPartyAPIInfo.", this.ThirdPartyAPIInfo);
            this.SetParamSimple(map, prefix + "InferParam", this.InferParam);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "SupplierId", this.SupplierId);
            this.SetParamSimple(map, prefix + "ModelInfoId", this.ModelInfoId);
        }
    }
}

