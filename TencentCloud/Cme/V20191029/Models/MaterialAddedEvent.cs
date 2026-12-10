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

namespace TencentCloud.Cme.V20191029.Models
{
    using System.Collections.Generic;

    public class MaterialAddedEvent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 添加的媒体 Id 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaterialIdSet")]
        public string[] MaterialIdSet{ get; set; }

        /// <summary>
        /// 添加的媒体归属。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Owner")]
        public Entity Owner{ get; set; }

        /// <summary>
        /// 添加的媒体分类路径。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassPath")]
        public string ClassPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MaterialIdSet.", this.MaterialIdSet);
            this.SetParamObj(map, prefix + "Owner.", this.Owner);
            this.SetParamSimple(map, prefix + "ClassPath", this.ClassPath);
        }
    }
}

