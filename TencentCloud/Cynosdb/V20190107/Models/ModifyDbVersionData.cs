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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class ModifyDbVersionData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>修改前版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldVersion")]
        public string OldVersion{ get; set; }

        /// <summary>
        /// <p>修改后版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewVersion")]
        public string NewVersion{ get; set; }

        /// <summary>
        /// <p>升级方式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeType")]
        public string UpgradeType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OldVersion", this.OldVersion);
            this.SetParamSimple(map, prefix + "NewVersion", this.NewVersion);
            this.SetParamSimple(map, prefix + "UpgradeType", this.UpgradeType);
        }
    }
}

