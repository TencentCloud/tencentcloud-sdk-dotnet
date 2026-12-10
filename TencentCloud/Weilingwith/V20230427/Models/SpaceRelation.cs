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

    public class SpaceRelation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 构件id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElementId")]
        public string ElementId{ get; set; }

        /// <summary>
        /// 构件名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElementName")]
        public string ElementName{ get; set; }

        /// <summary>
        /// 空间层级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public ulong? Level{ get; set; }

        /// <summary>
        /// 空间编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceCode")]
        public string SpaceCode{ get; set; }

        /// <summary>
        /// 父级空间编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentSpaceCode")]
        public string ParentSpaceCode{ get; set; }

        /// <summary>
        /// 子构件信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Children")]
        public SpaceRelation[] Children{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ElementId", this.ElementId);
            this.SetParamSimple(map, prefix + "ElementName", this.ElementName);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "SpaceCode", this.SpaceCode);
            this.SetParamSimple(map, prefix + "ParentSpaceCode", this.ParentSpaceCode);
            this.SetParamArrayObj(map, prefix + "Children.", this.Children);
        }
    }
}

