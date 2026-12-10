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

namespace TencentCloud.Iotvideo.V20201215.Models
{
    using System.Collections.Generic;

    public class ProductModelDefinition : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 产品ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public string ProductId{ get; set; }

        /// <summary>
        /// 模型定义
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelDefine")]
        public string ModelDefine{ get; set; }

        /// <summary>
        /// 更新时间，秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }

        /// <summary>
        /// 创建时间，秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// 产品所属分类的模型快照（产品创建时刻的）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryModel")]
        public string CategoryModel{ get; set; }

        /// <summary>
        /// 产品的连接类型的模型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetTypeModel")]
        public string NetTypeModel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamSimple(map, prefix + "ModelDefine", this.ModelDefine);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "CategoryModel", this.CategoryModel);
            this.SetParamSimple(map, prefix + "NetTypeModel", this.NetTypeModel);
        }
    }
}

