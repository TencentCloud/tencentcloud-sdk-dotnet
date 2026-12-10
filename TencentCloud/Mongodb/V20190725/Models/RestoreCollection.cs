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

namespace TencentCloud.Mongodb.V20190725.Models
{
    using System.Collections.Generic;

    public class RestoreCollection : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 待回档的原collection
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldCollection")]
        public string OldCollection{ get; set; }

        /// <summary>
        /// 回档后的collection
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewCollection")]
        public string NewCollection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OldCollection", this.OldCollection);
            this.SetParamSimple(map, prefix + "NewCollection", this.NewCollection);
        }
    }
}

