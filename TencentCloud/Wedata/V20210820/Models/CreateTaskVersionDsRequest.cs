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

    public class CreateTaskVersionDsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Task")]
        public BatchCreateTaskVersionDTO Task{ get; set; }

        /// <summary>
        /// <p>是否需要校验父任务已经提交到调度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedCheckParentSubmitted")]
        public bool? NeedCheckParentSubmitted{ get; set; }

        /// <summary>
        /// <p>是否自动运行</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRun")]
        public bool? AutoRun{ get; set; }

        /// <summary>
        /// <p>项目ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// 请求来源，WEB 前端；CLIENT 客户端
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestFromSource")]
        public string RequestFromSource{ get; set; }

        /// <summary>
        /// <p>告警方式:email-邮件;sms-短信;wecom-企业微信</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmWays")]
        public string AlarmWays{ get; set; }

        /// <summary>
        /// <p>告警对象:1-项目管理员，2-任务责任人</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmRecipientTypes")]
        public string AlarmRecipientTypes{ get; set; }

        /// <summary>
        /// <p>是否需要校验循环依赖，默认为 true，如果使用了 CheckTaskCycleLink 和 CheckTaskCycleConfiguration 两个接口校验成功可以传 false，后台服务器不再做校验</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCheckTaskCycleLink")]
        public bool? EnableCheckTaskCycleLink{ get; set; }

        /// <summary>
        /// <p>是否需要补录中间实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableMakeUp")]
        public bool? EnableMakeUp{ get; set; }

        /// <summary>
        /// <p>指定审批人列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssignApprovalList")]
        public string[] AssignApprovalList{ get; set; }

        /// <summary>
        /// <p>MAKEUP:补录缺失的实例;FORCE_SUCCESS:将缺失的实例置成功;SKIP:不处理，忽略缺失的实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MissingInstanceStrategy")]
        public string MissingInstanceStrategy{ get; set; }

        /// <summary>
        /// foreach 任务本次要提交的子任务ID。不传表示提交全部子任务（与历史行为一致）；空数组表示只提交父任务（start/end 恒定提交）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedSonTaskIds")]
        public string[] SelectedSonTaskIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Task.", this.Task);
            this.SetParamSimple(map, prefix + "NeedCheckParentSubmitted", this.NeedCheckParentSubmitted);
            this.SetParamSimple(map, prefix + "AutoRun", this.AutoRun);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "RequestFromSource", this.RequestFromSource);
            this.SetParamSimple(map, prefix + "AlarmWays", this.AlarmWays);
            this.SetParamSimple(map, prefix + "AlarmRecipientTypes", this.AlarmRecipientTypes);
            this.SetParamSimple(map, prefix + "EnableCheckTaskCycleLink", this.EnableCheckTaskCycleLink);
            this.SetParamSimple(map, prefix + "EnableMakeUp", this.EnableMakeUp);
            this.SetParamArraySimple(map, prefix + "AssignApprovalList.", this.AssignApprovalList);
            this.SetParamSimple(map, prefix + "MissingInstanceStrategy", this.MissingInstanceStrategy);
            this.SetParamArraySimple(map, prefix + "SelectedSonTaskIds.", this.SelectedSonTaskIds);
        }
    }
}

