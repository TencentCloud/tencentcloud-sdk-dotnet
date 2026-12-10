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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class DeleteBackUpDataRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 任务id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackUpJobId")]
        public long? BackUpJobId{ get; set; }

        /// <summary>
        /// 是否删除所有实例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDeleteAll")]
        public bool? IsDeleteAll{ get; set; }

        /// <summary>
        /// true代表恢复删除隔离中的job 默认false就是删除
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRecover")]
        public bool? IsRecover{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "BackUpJobId", this.BackUpJobId);
            this.SetParamSimple(map, prefix + "IsDeleteAll", this.IsDeleteAll);
            this.SetParamSimple(map, prefix + "IsRecover", this.IsRecover);
        }
    }
}

