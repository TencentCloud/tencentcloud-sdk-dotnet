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

namespace TencentCloud.Weilingwith.V20230427.Models
{
    using System.Collections.Generic;

    public class ModelInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 工作空间id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public long? WorkspaceId{ get; set; }

        /// <summary>
        /// 模型名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// 物模型id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }

        /// <summary>
        /// 关联产品信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedProduct")]
        public RelatedProduct[] RelatedProduct{ get; set; }

        /// <summary>
        /// 设备类型名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceTypeName")]
        public string DeviceTypeName{ get; set; }

        /// <summary>
        /// 设备类型id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// 物模型类型，产品模型/标准模型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelType")]
        public long? ModelType{ get; set; }

        /// <summary>
        /// 模型参数内容,有效字段为"x-json:"后的字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelParams")]
        public string ModelParams{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamArrayObj(map, prefix + "RelatedProduct.", this.RelatedProduct);
            this.SetParamSimple(map, prefix + "DeviceTypeName", this.DeviceTypeName);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "ModelType", this.ModelType);
            this.SetParamSimple(map, prefix + "ModelParams", this.ModelParams);
        }
    }
}

