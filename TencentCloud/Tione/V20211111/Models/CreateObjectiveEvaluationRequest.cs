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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class CreateObjectiveEvaluationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// <p>名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>模型配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Models")]
        public EvalModel[] Models{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>创建来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateSource")]
        public string CreateSource{ get; set; }

        /// <summary>
        /// <p>计费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// <p>资源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// <p>预付费资源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public ResourceInfo Resources{ get; set; }

        /// <summary>
        /// <p>资源类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>资源组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupName")]
        public string ResourceGroupName{ get; set; }

        /// <summary>
        /// <p>资源组类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupSWType")]
        public string ResourceGroupSWType{ get; set; }

        /// <summary>
        /// <p>部署类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployType")]
        public string DeployType{ get; set; }

        /// <summary>
        /// <p>单副本下的实例数，仅在部署类型为DIST时生效，默认1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstancePerReplicas")]
        public long? InstancePerReplicas{ get; set; }

        /// <summary>
        /// <p>标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>评测集</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputDatasets")]
        public SimpleCFSConfig[] InputDatasets{ get; set; }

        /// <summary>
        /// <p>后付费资源信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypeAlias")]
        public string InstanceTypeAlias{ get; set; }

        /// <summary>
        /// <p>草稿-&gt;任务需填写</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>评测模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>自定义评测模式评测集资源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobResource")]
        public EvaluationResource JobResource{ get; set; }

        /// <summary>
        /// <p>评测模板</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationTemplate")]
        public EvaluationTemplate EvaluationTemplate{ get; set; }

        /// <summary>
        /// <p>评测次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Repetition")]
        public ulong? Repetition{ get; set; }

        /// <summary>
        /// <p>资源供应属性；SupplyType: TIDE 潮汐 / SPOT 竞价 / 空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceSupplyAttribute")]
        public ResourceSupplyAttribute ResourceSupplyAttribute{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArrayObj(map, prefix + "Models.", this.Models);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CreateSource", this.CreateSource);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamObj(map, prefix + "Resources.", this.Resources);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "ResourceGroupName", this.ResourceGroupName);
            this.SetParamSimple(map, prefix + "ResourceGroupSWType", this.ResourceGroupSWType);
            this.SetParamSimple(map, prefix + "DeployType", this.DeployType);
            this.SetParamSimple(map, prefix + "InstancePerReplicas", this.InstancePerReplicas);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "InputDatasets.", this.InputDatasets);
            this.SetParamSimple(map, prefix + "InstanceTypeAlias", this.InstanceTypeAlias);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamObj(map, prefix + "JobResource.", this.JobResource);
            this.SetParamObj(map, prefix + "EvaluationTemplate.", this.EvaluationTemplate);
            this.SetParamSimple(map, prefix + "Repetition", this.Repetition);
            this.SetParamObj(map, prefix + "ResourceSupplyAttribute.", this.ResourceSupplyAttribute);
        }
    }
}

