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

namespace TencentCloud.Cbs.V20170312.Models
{
    using System.Collections.Generic;

    public class DeleteDiskSecurityConfigurationsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否删除BindAutoSnapshotPolicy项配置， 为true时，删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindAutoSnapshotPolicy")]
        public bool? BindAutoSnapshotPolicy{ get; set; }

        /// <summary>
        /// <p>是否删除BackupDeleteDisk项配置， 为true时，删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupDeleteDisk")]
        public bool? BackupDeleteDisk{ get; set; }

        /// <summary>
        /// <p>需要额外关闭的配置类型列表。</p><p>枚举值：</p><ul><li>DEFAULT_ENCRYPTION： 关闭当前地域的默认加密配置</li></ul><p>不传或传空数组表示不关闭默认加密。包含 DEFAULT_ENCRYPTION 时不能同时传入 BindAutoSnapshotPolicy 或 BackupDeleteDisk，否则返回 InvalidParameter。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigurationTypes")]
        public string[] ConfigurationTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BindAutoSnapshotPolicy", this.BindAutoSnapshotPolicy);
            this.SetParamSimple(map, prefix + "BackupDeleteDisk", this.BackupDeleteDisk);
            this.SetParamArraySimple(map, prefix + "ConfigurationTypes.", this.ConfigurationTypes);
        }
    }
}

