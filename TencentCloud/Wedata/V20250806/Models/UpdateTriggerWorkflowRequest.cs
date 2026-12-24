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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class UpdateTriggerWorkflowRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>项目ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>工作流ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowId")]
        public string WorkflowId{ get; set; }

        /// <summary>
        /// <p>工作流名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowName")]
        public string WorkflowName{ get; set; }

        /// <summary>
        /// <p>责任人ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowDesc")]
        public string WorkflowDesc{ get; set; }

        /// <summary>
        /// <p>工作流参数列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowParams")]
        public ParamInfo[] WorkflowParams{ get; set; }

        /// <summary>
        /// <p>统一调度参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerWorkflowSchedulerConfigurations")]
        public WorkflowTriggerConfig[] TriggerWorkflowSchedulerConfigurations{ get; set; }

        /// <summary>
        /// <p>BundleId项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleId")]
        public string BundleId{ get; set; }

        /// <summary>
        /// <p>Bundle信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleInfo")]
        public string BundleInfo{ get; set; }

        /// <summary>
        /// <p>通用参数配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GeneralTaskParams")]
        public WorkflowGeneralTaskParam[] GeneralTaskParams{ get; set; }

        /// <summary>
        /// <p>调度运行配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerWorkflowRunConfiguration")]
        public WorkflowRunConfig TriggerWorkflowRunConfiguration{ get; set; }

        /// <summary>
        /// <p>Trigger 状态 启动ACTIVE，暂停PAUSED。配置完之后，内部的SchedulerStatus可不配置，如果配置，内容会被改值覆盖。</p><p>枚举值：</p><ul><li>ACTIVE： 启动</li><li>PAUSED： 暂停</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulerStatus")]
        public string SchedulerStatus{ get; set; }

        /// <summary>
        /// <p>触发方式：定时触发：TIME_TRIGGER、文件到达触发：FILE_ARRIVAL、表更新触发：TABLE_UPDATE、持续运行：CONTINUE_RUN 。配置完之后，内部的TriggerMode状态可不配置，如果配置，内容会被该值覆盖。</p><p>枚举值：</p><ul><li>TIME_TRIGGER： 定时触发</li><li>FILE_ARRIVAL： 文件到达</li><li>TABLE_UPDATE： 表更新</li><li>CONTINUE_RUN： 持续运行</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerMode")]
        public string TriggerMode{ get; set; }

        /// <summary>
        /// <p>运行账号ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecuteUserUin")]
        public string ExecuteUserUin{ get; set; }

        /// <summary>
        /// <p>工作流标签列表。不传则不修改；传空数组则清空；传值则整体覆盖。同一标签Key只能选一个Value，标签需在数据资产中已存在</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowLabels")]
        public WorkflowLabel[] WorkflowLabels{ get; set; }

        /// <summary>
        /// <p>工作流级统一重试模式</p><p>调整重试模式时，统一调度参数TriggerWorkflowSchedulerConfigurations[0]不能为空且TriggerMode应当为CONTINUE_RUN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryConfig")]
        public WorkflowRetryConfig RetryConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "WorkflowId", this.WorkflowId);
            this.SetParamSimple(map, prefix + "WorkflowName", this.WorkflowName);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "WorkflowDesc", this.WorkflowDesc);
            this.SetParamArrayObj(map, prefix + "WorkflowParams.", this.WorkflowParams);
            this.SetParamArrayObj(map, prefix + "TriggerWorkflowSchedulerConfigurations.", this.TriggerWorkflowSchedulerConfigurations);
            this.SetParamSimple(map, prefix + "BundleId", this.BundleId);
            this.SetParamSimple(map, prefix + "BundleInfo", this.BundleInfo);
            this.SetParamArrayObj(map, prefix + "GeneralTaskParams.", this.GeneralTaskParams);
            this.SetParamObj(map, prefix + "TriggerWorkflowRunConfiguration.", this.TriggerWorkflowRunConfiguration);
            this.SetParamSimple(map, prefix + "SchedulerStatus", this.SchedulerStatus);
            this.SetParamSimple(map, prefix + "TriggerMode", this.TriggerMode);
            this.SetParamSimple(map, prefix + "ExecuteUserUin", this.ExecuteUserUin);
            this.SetParamArrayObj(map, prefix + "WorkflowLabels.", this.WorkflowLabels);
            this.SetParamObj(map, prefix + "RetryConfig.", this.RetryConfig);
        }
    }
}

