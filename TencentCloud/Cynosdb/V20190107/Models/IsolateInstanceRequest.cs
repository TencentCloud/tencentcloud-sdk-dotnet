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

    public class IsolateInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>实例ID数组，例如[&quot;cynosdbbmysql-ins-asd&quot;,&quot;cynosdbmysql-ins-zxc&quot;]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIdList")]
        public string[] InstanceIdList{ get; set; }

        /// <summary>
        /// <p>该参数已废弃</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbType")]
        public string DbType{ get; set; }

        /// <summary>
        /// <p>实例退还原因类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolateReasonTypes")]
        public long?[] IsolateReasonTypes{ get; set; }

        /// <summary>
        /// <p>实例退还原因补充</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolateReason")]
        public string IsolateReason{ get; set; }

        /// <summary>
        /// <p>保留备份</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SaveBackup")]
        public bool? SaveBackup{ get; set; }

        /// <summary>
        /// <p>立即彻底删除RO实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImmediateRecycleRo")]
        public bool? ImmediateRecycleRo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamArraySimple(map, prefix + "InstanceIdList.", this.InstanceIdList);
            this.SetParamSimple(map, prefix + "DbType", this.DbType);
            this.SetParamArraySimple(map, prefix + "IsolateReasonTypes.", this.IsolateReasonTypes);
            this.SetParamSimple(map, prefix + "IsolateReason", this.IsolateReason);
            this.SetParamSimple(map, prefix + "SaveBackup", this.SaveBackup);
            this.SetParamSimple(map, prefix + "ImmediateRecycleRo", this.ImmediateRecycleRo);
        }
    }
}

