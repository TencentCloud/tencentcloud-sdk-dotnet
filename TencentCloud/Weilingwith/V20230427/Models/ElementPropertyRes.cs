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

    public class ElementPropertyRes : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 建筑id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildingId")]
        public string BuildingId{ get; set; }

        /// <summary>
        /// 构件id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElementId")]
        public string ElementId{ get; set; }

        /// <summary>
        /// 构件属性集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PropertySet")]
        public ElementProperty[] PropertySet{ get; set; }

        /// <summary>
        /// 构件地理坐标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Coordinates")]
        public ElementCoordinates Coordinates{ get; set; }

        /// <summary>
        /// 构件偏移量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Translate")]
        public ElementTranslate Translate{ get; set; }

        /// <summary>
        /// 构件名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElementName")]
        public string ElementName{ get; set; }

        /// <summary>
        /// 构件类型代码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityTypeCode")]
        public string EntityTypeCode{ get; set; }

        /// <summary>
        /// 构件类型名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityTypeName")]
        public string EntityTypeName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BuildingId", this.BuildingId);
            this.SetParamSimple(map, prefix + "ElementId", this.ElementId);
            this.SetParamArrayObj(map, prefix + "PropertySet.", this.PropertySet);
            this.SetParamObj(map, prefix + "Coordinates.", this.Coordinates);
            this.SetParamObj(map, prefix + "Translate.", this.Translate);
            this.SetParamSimple(map, prefix + "ElementName", this.ElementName);
            this.SetParamSimple(map, prefix + "EntityTypeCode", this.EntityTypeCode);
            this.SetParamSimple(map, prefix + "EntityTypeName", this.EntityTypeName);
        }
    }
}

