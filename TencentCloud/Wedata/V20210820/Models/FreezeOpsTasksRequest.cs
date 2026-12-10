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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class FreezeOpsTasksRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tasks")]
        public SimpleTaskInfo[] Tasks{ get; set; }

        /// <summary>
        /// 任务操作是否消息通知下游任务责任人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateIsInform")]
        public bool? OperateIsInform{ get; set; }

        /// <summary>
        /// 是否终止已生成的实例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KillInstance")]
        public bool? KillInstance{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Tasks.", this.Tasks);
            this.SetParamSimple(map, prefix + "OperateIsInform", this.OperateIsInform);
            this.SetParamSimple(map, prefix + "KillInstance", this.KillInstance);
        }
    }
}

