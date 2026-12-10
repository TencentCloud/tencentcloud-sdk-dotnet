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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class EyeFinalItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>球镜</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sph")]
        public BaseItem3 Sph{ get; set; }

        /// <summary>
        /// <p>柱镜</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cyl")]
        public BaseItem3 Cyl{ get; set; }

        /// <summary>
        /// <p>轴位</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ax")]
        public BaseItem3 Ax{ get; set; }

        /// <summary>
        /// <p>等效球镜</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Se")]
        public BaseItem2 Se{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Sph.", this.Sph);
            this.SetParamObj(map, prefix + "Cyl.", this.Cyl);
            this.SetParamObj(map, prefix + "Ax.", this.Ax);
            this.SetParamObj(map, prefix + "Se.", this.Se);
        }
    }
}

