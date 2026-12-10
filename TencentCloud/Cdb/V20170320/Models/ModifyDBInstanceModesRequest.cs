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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class ModifyDBInstanceModesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例ID，格式如：cdb-c1nl9rpv，与云数据库控制台页面中显示的实例ID相同。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>云数据库的模式，目前仅支持传入 &quot;protectMode&quot; 表示修改主从同步方式。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>数据同步方式，可选值：0-异步复制，1-半同步复制，2-强同步复制。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectMode")]
        public long? ProtectMode{ get; set; }

        /// <summary>
        /// <p>支持半同步自定义降级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SemiSyncAutoDegrade")]
        public bool? SemiSyncAutoDegrade{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "ProtectMode", this.ProtectMode);
            this.SetParamSimple(map, prefix + "SemiSyncAutoDegrade", this.SemiSyncAutoDegrade);
        }
    }
}

