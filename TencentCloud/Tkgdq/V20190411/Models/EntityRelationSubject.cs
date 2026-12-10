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

namespace TencentCloud.Tkgdq.V20190411.Models
{
    using System.Collections.Generic;

    public class EntityRelationSubject : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Subject对应id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string[] Id{ get; set; }

        /// <summary>
        /// Subject对应name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string[] Name{ get; set; }

        /// <summary>
        /// Subject对应popular
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Popular")]
        public long?[] Popular{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Id.", this.Id);
            this.SetParamArraySimple(map, prefix + "Name.", this.Name);
            this.SetParamArraySimple(map, prefix + "Popular.", this.Popular);
        }
    }
}

