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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class EmptyDirOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// -
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableMemory")]
        public bool? EnableMemory{ get; set; }

        /// <summary>
        /// -
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageCapacity")]
        public long? StorageCapacity{ get; set; }

        /// <summary>
        /// -
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageUnit")]
        public string StorageUnit{ get; set; }

        /// <summary>
        /// -
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SizeLimit")]
        public string SizeLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnableMemory", this.EnableMemory);
            this.SetParamSimple(map, prefix + "StorageCapacity", this.StorageCapacity);
            this.SetParamSimple(map, prefix + "StorageUnit", this.StorageUnit);
            this.SetParamSimple(map, prefix + "SizeLimit", this.SizeLimit);
        }
    }
}

