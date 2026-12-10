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

namespace TencentCloud.Mariadb.V20170312.Models
{
    using System.Collections.Generic;

    public class ModifyBackupTimeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID，形如：tdsql-ow728lmc，可以通过 DescribeDBInstances 查询实例详情获得。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 每天备份执行的区间的开始时间，格式 mm:ss，形如 22:00
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartBackupTime")]
        public string StartBackupTime{ get; set; }

        /// <summary>
        /// 每天备份执行的区间的结束时间，格式 mm:ss，形如 23:59
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndBackupTime")]
        public string EndBackupTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "StartBackupTime", this.StartBackupTime);
            this.SetParamSimple(map, prefix + "EndBackupTime", this.EndBackupTime);
        }
    }
}

