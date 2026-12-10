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

    public class CreateModelServiceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// <p>新增版本时需要填写</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGroupId")]
        public string ServiceGroupId{ get; set; }

        /// <summary>
        /// <p>不超过60个字，仅支持英文、数字、下划线&quot;_&quot;、短横&quot;-&quot;，只能以英文、数字开头</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGroupName")]
        public string ServiceGroupName{ get; set; }

        /// <summary>
        /// <p>模型服务的描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceDescription")]
        public string ServiceDescription{ get; set; }

        /// <summary>
        /// <p>付费模式,有 PREPAID （包年包月）和 POSTPAID_BY_HOUR（按量付费）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// <p>预付费模式下所属的资源组id，同服务组下唯一</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// <p>模型信息，需要挂载模型时填写</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelInfo")]
        public ModelInfo ModelInfo{ get; set; }

        /// <summary>
        /// <p>镜像信息，配置服务运行所需的镜像地址等信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageInfo")]
        public ImageInfo ImageInfo{ get; set; }

        /// <summary>
        /// <p>环境变量，可选参数，用于配置容器中的环境变量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Env")]
        public EnvVar[] Env{ get; set; }

        /// <summary>
        /// <p>资源描述，指定包年包月模式下的cpu,mem,gpu等信息，后付费无需填写</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public ResourceInfo Resources{ get; set; }

        /// <summary>
        /// <p>使用DescribeBillingSpecs接口返回的规格列表中的值，或者参考实例列表:<br>TI.S.MEDIUM.POST    2C4G<br>TI.S.LARGE.POST    4C8G<br>TI.S.2XLARGE16.POST    8C16G<br>TI.S.2XLARGE32.POST    8C32G<br>TI.S.4XLARGE32.POST    16C32G<br>TI.S.4XLARGE64.POST    16C64G<br>TI.S.6XLARGE48.POST    24C48G<br>TI.S.6XLARGE96.POST    24C96G<br>TI.S.8XLARGE64.POST    32C64G<br>TI.S.8XLARGE128.POST 32C128G<br>TI.GN7.LARGE20.POST    4C20G T4<em>1/4<br>TI.GN7.2XLARGE40.POST    10C40G T4</em>1/2<br>TI.GN7.2XLARGE32.POST    8C32G T4<em>1<br>TI.GN7.5XLARGE80.POST    20C80G T4</em>1<br>TI.GN7.8XLARGE128.POST    32C128G T4<em>1<br>TI.GN7.10XLARGE160.POST    40C160G T4</em>2<br>TI.GN7.20XLARGE320.POST    80C320G T4*4</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>扩缩容类型 支持：自动 - &quot;AUTO&quot;, 手动 - &quot;MANUAL&quot;,默认为MANUAL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScaleMode")]
        public string ScaleMode{ get; set; }

        /// <summary>
        /// <p>实例数量, 不同计费模式和调节模式下对应关系如下<br>PREPAID 和 POSTPAID_BY_HOUR:<br>手动调节模式下对应 实例数量<br>自动调节模式下对应 基于时间的默认策略的实例数量<br>HYBRID_PAID:<br>后付费实例手动调节模式下对应 实例数量<br>后付费实例自动调节模式下对应 时间策略的默认策略的实例数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Replicas")]
        public long? Replicas{ get; set; }

        /// <summary>
        /// <p>自动伸缩信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HorizontalPodAutoscaler")]
        public HorizontalPodAutoscaler HorizontalPodAutoscaler{ get; set; }

        /// <summary>
        /// <p>是否开启日志投递，开启后需填写配置投递到指定cls</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogEnable")]
        public bool? LogEnable{ get; set; }

        /// <summary>
        /// <p>日志配置，需要投递服务日志到指定cls时填写</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfig")]
        public LogConfig LogConfig{ get; set; }

        /// <summary>
        /// <p>是否开启接口鉴权，开启后自动生成token信息，访问需要token鉴权</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationEnable")]
        public bool? AuthorizationEnable{ get; set; }

        /// <summary>
        /// <p>腾讯云标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>是否新增版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewVersion")]
        public bool? NewVersion{ get; set; }

        /// <summary>
        /// <p>定时任务配置，使用定时策略时填写</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CronScaleJobs")]
        public CronScaleJob[] CronScaleJobs{ get; set; }

        /// <summary>
        /// <p>自动伸缩策略配置 HPA : 通过HPA进行弹性伸缩 CRON 通过定时任务进行伸缩</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScaleStrategy")]
        public string ScaleStrategy{ get; set; }

        /// <summary>
        /// <p>计费模式[HYBRID_PAID]时生效, 用于标识混合计费模式下的预付费实例数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HybridBillingPrepaidReplicas")]
        public long? HybridBillingPrepaidReplicas{ get; set; }

        /// <summary>
        /// <p>[AUTO_ML 自动学习，自动学习正式发布 AUTO_ML_FORMAL, DEFAULT 默认]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateSource")]
        public string CreateSource{ get; set; }

        /// <summary>
        /// <p>是否开启模型的热更新。默认不开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelHotUpdateEnable")]
        public bool? ModelHotUpdateEnable{ get; set; }

        /// <summary>
        /// <p>定时停止配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduledAction")]
        public ScheduledAction ScheduledAction{ get; set; }

        /// <summary>
        /// <p>挂载配置，目前只支持CFS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeMount")]
        public VolumeMount VolumeMount{ get; set; }

        /// <summary>
        /// <p>服务限速限流相关配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceLimit")]
        public ServiceLimit ServiceLimit{ get; set; }

        /// <summary>
        /// <p>回调地址，用于回调创建服务状态信息，回调格式&amp;内容详情见：<a href="https://cloud.tencent.com/document/product/851/84292">TI-ONE 接口回调说明</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackUrl")]
        public string CallbackUrl{ get; set; }

        /// <summary>
        /// <p>是否开启模型的加速, 仅对StableDiffusion(动态加速)格式的模型有效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelTurboEnable")]
        public bool? ModelTurboEnable{ get; set; }

        /// <summary>
        /// <p>服务分类</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceCategory")]
        public string ServiceCategory{ get; set; }

        /// <summary>
        /// <p>服务的启动命令，如遇特殊字符导致配置失败，可使用CommandBase64参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Command")]
        public string Command{ get; set; }

        /// <summary>
        /// <p>是否开启TIONE内网访问外部，此功能仅支持后付费机型与从TIONE平台购买的预付费机型；使用从CVM选择资源组时此配置不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceEIP")]
        public ServiceEIP ServiceEIP{ get; set; }

        /// <summary>
        /// <p>服务的启动命令，以base64格式进行输入，与Command同时配置时，仅当前参数生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandBase64")]
        public string CommandBase64{ get; set; }

        /// <summary>
        /// <p>服务端口，仅在非内置镜像时生效，默认8501。不支持输入8501-8510,6006,9092</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServicePort")]
        public long? ServicePort{ get; set; }

        /// <summary>
        /// <p>服务的部署类型 [标准部署，分布式多机部署，] 默认STANDARD</p><p>枚举值：</p><ul><li>STANDARD： 标准部署</li><li>DIST： 多机分布式部署</li><li>ROLE_SET： 多角色部署</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployType")]
        public string DeployType{ get; set; }

        /// <summary>
        /// <p>单副本下的实例数，仅在部署类型为DIST时生效，默认1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstancePerReplicas")]
        public long? InstancePerReplicas{ get; set; }

        /// <summary>
        /// <p>服务的优雅退出时限。单位为秒，默认值为30，最小为1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TerminationGracePeriodSeconds")]
        public long? TerminationGracePeriodSeconds{ get; set; }

        /// <summary>
        /// <p>服务实例停止前执行的命令，执行完毕或执行时间超过优雅退出时限后实例结束</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreStopCommand")]
        public string[] PreStopCommand{ get; set; }

        /// <summary>
        /// <p>是否启用 grpc 端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GrpcEnable")]
        public bool? GrpcEnable{ get; set; }

        /// <summary>
        /// <p>健康探针</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthProbe")]
        public HealthProbe HealthProbe{ get; set; }

        /// <summary>
        /// <p>滚动更新策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollingUpdate")]
        public RollingUpdate RollingUpdate{ get; set; }

        /// <summary>
        /// <p>sidecar配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sidecar")]
        public SidecarSpec Sidecar{ get; set; }

        /// <summary>
        /// <p>数据盘批量挂载配置，当前仅支持CFS，仅针对“模型来源-腾讯云存储、模型来源-腾讯云容器镜像、模型来源-资源组、模型来源-数据源”。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeMounts")]
        public VolumeMount[] VolumeMounts{ get; set; }

        /// <summary>
        /// <p>调度策略 [binpack] 优先占满整机，尽量避免碎卡（默认值）[spread] 优先分散在各个节点，确保服务高可用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulingStrategy")]
        public string SchedulingStrategy{ get; set; }

        /// <summary>
        /// <p>网关日志投递相关配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayLogConfig")]
        public LogConfig GatewayLogConfig{ get; set; }

        /// <summary>
        /// <p>网关相关配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayConfig")]
        public GatewayConfig GatewayConfig{ get; set; }

        /// <summary>
        /// <p>资源供应属性(潮汐/竞价等供应模式);空表示常规按量后付费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceSupplyAttribute")]
        public ResourceSupplyAttribute ResourceSupplyAttribute{ get; set; }

        /// <summary>
        /// <p>推理模板 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferTemplateId")]
        public string InferTemplateId{ get; set; }

        /// <summary>
        /// <p>服务的优先级</p><p>取值范围：[0, 9]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public long? Priority{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamSimple(map, prefix + "ServiceGroupId", this.ServiceGroupId);
            this.SetParamSimple(map, prefix + "ServiceGroupName", this.ServiceGroupName);
            this.SetParamSimple(map, prefix + "ServiceDescription", this.ServiceDescription);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamObj(map, prefix + "ModelInfo.", this.ModelInfo);
            this.SetParamObj(map, prefix + "ImageInfo.", this.ImageInfo);
            this.SetParamArrayObj(map, prefix + "Env.", this.Env);
            this.SetParamObj(map, prefix + "Resources.", this.Resources);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "ScaleMode", this.ScaleMode);
            this.SetParamSimple(map, prefix + "Replicas", this.Replicas);
            this.SetParamObj(map, prefix + "HorizontalPodAutoscaler.", this.HorizontalPodAutoscaler);
            this.SetParamSimple(map, prefix + "LogEnable", this.LogEnable);
            this.SetParamObj(map, prefix + "LogConfig.", this.LogConfig);
            this.SetParamSimple(map, prefix + "AuthorizationEnable", this.AuthorizationEnable);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "NewVersion", this.NewVersion);
            this.SetParamArrayObj(map, prefix + "CronScaleJobs.", this.CronScaleJobs);
            this.SetParamSimple(map, prefix + "ScaleStrategy", this.ScaleStrategy);
            this.SetParamSimple(map, prefix + "HybridBillingPrepaidReplicas", this.HybridBillingPrepaidReplicas);
            this.SetParamSimple(map, prefix + "CreateSource", this.CreateSource);
            this.SetParamSimple(map, prefix + "ModelHotUpdateEnable", this.ModelHotUpdateEnable);
            this.SetParamObj(map, prefix + "ScheduledAction.", this.ScheduledAction);
            this.SetParamObj(map, prefix + "VolumeMount.", this.VolumeMount);
            this.SetParamObj(map, prefix + "ServiceLimit.", this.ServiceLimit);
            this.SetParamSimple(map, prefix + "CallbackUrl", this.CallbackUrl);
            this.SetParamSimple(map, prefix + "ModelTurboEnable", this.ModelTurboEnable);
            this.SetParamSimple(map, prefix + "ServiceCategory", this.ServiceCategory);
            this.SetParamSimple(map, prefix + "Command", this.Command);
            this.SetParamObj(map, prefix + "ServiceEIP.", this.ServiceEIP);
            this.SetParamSimple(map, prefix + "CommandBase64", this.CommandBase64);
            this.SetParamSimple(map, prefix + "ServicePort", this.ServicePort);
            this.SetParamSimple(map, prefix + "DeployType", this.DeployType);
            this.SetParamSimple(map, prefix + "InstancePerReplicas", this.InstancePerReplicas);
            this.SetParamSimple(map, prefix + "TerminationGracePeriodSeconds", this.TerminationGracePeriodSeconds);
            this.SetParamArraySimple(map, prefix + "PreStopCommand.", this.PreStopCommand);
            this.SetParamSimple(map, prefix + "GrpcEnable", this.GrpcEnable);
            this.SetParamObj(map, prefix + "HealthProbe.", this.HealthProbe);
            this.SetParamObj(map, prefix + "RollingUpdate.", this.RollingUpdate);
            this.SetParamObj(map, prefix + "Sidecar.", this.Sidecar);
            this.SetParamArrayObj(map, prefix + "VolumeMounts.", this.VolumeMounts);
            this.SetParamSimple(map, prefix + "SchedulingStrategy", this.SchedulingStrategy);
            this.SetParamObj(map, prefix + "GatewayLogConfig.", this.GatewayLogConfig);
            this.SetParamObj(map, prefix + "GatewayConfig.", this.GatewayConfig);
            this.SetParamObj(map, prefix + "ResourceSupplyAttribute.", this.ResourceSupplyAttribute);
            this.SetParamSimple(map, prefix + "InferTemplateId", this.InferTemplateId);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
        }
    }
}

