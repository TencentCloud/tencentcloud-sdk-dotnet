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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class ChangePwdTaskDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资产信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Device")]
        public Device Device{ get; set; }

        /// <summary>
        /// 资产账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Account")]
        public string Account{ get; set; }

        /// <summary>
        /// 上次改密结果。0-未改密  1-改密成功 2-改密失败,3-改密中，4-改密超时
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastChangeStatus")]
        public ulong? LastChangeStatus{ get; set; }

        /// <summary>
        /// 改密任务状态，0-待执行，1-执行完成，2-执行失败，3-执行中，4-执行超时
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public ulong? TaskStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Device.", this.Device);
            this.SetParamSimple(map, prefix + "Account", this.Account);
            this.SetParamSimple(map, prefix + "LastChangeStatus", this.LastChangeStatus);
            this.SetParamSimple(map, prefix + "TaskStatus", this.TaskStatus);
        }
    }
}

