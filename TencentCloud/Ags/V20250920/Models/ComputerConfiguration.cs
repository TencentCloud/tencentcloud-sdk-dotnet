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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class ComputerConfiguration : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>waa沙箱工具配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WAAConfiguration")]
        public WAAConfiguration WAAConfiguration{ get; set; }

        /// <summary>
        /// <p>配置内置 OSWorld</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OSWorldConfiguration")]
        public OSWorldConfiguration OSWorldConfiguration{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "WAAConfiguration.", this.WAAConfiguration);
            this.SetParamObj(map, prefix + "OSWorldConfiguration.", this.OSWorldConfiguration);
        }
    }
}

