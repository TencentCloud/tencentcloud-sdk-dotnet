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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class ModifyAlarmReceiversRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 需要修改接收人的策略组Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public long? GroupId{ get; set; }

        /// <summary>
        /// 必填。固定为“monitor”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// 新接收人信息, 没有填写则删除所有接收人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiverInfos")]
        public ReceiverInfo[] ReceiverInfos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamArrayObj(map, prefix + "ReceiverInfos.", this.ReceiverInfos);
        }
    }
}

