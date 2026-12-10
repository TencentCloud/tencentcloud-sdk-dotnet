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

    public class Resource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务实例ID，如bh-saas-s3ed4r5e</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>地域编码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApCode")]
        public string ApCode{ get; set; }

        /// <summary>
        /// <p>服务实例规格信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SvArgs")]
        public string SvArgs{ get; set; }

        /// <summary>
        /// <p>VPC ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>服务规格对应的资产数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nodes")]
        public ulong? Nodes{ get; set; }

        /// <summary>
        /// <p>自动续费标记，0 - 表示默认状态，1 - 表示自动续费，2 - 表示明确不自动续费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public ulong? RenewFlag{ get; set; }

        /// <summary>
        /// <p>过期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>资源状态，0 - 未初始化，1 - 正常，2 - 隔离，3 - 销毁，4 - 初始化失败，5 - 初始化中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>服务实例名，如T-Sec-堡垒机（SaaS型）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// <p>定价模型ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pid")]
        public ulong? Pid{ get; set; }

        /// <summary>
        /// <p>资源创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>商品码, p_cds_dasb</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCode")]
        public string ProductCode{ get; set; }

        /// <summary>
        /// <p>子商品码, sp_cds_dasb_bh_saas</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductCode")]
        public string SubProductCode{ get; set; }

        /// <summary>
        /// <p>可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>是否过期，true-过期，false-未过期</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Expired")]
        public bool? Expired{ get; set; }

        /// <summary>
        /// <p>是否开通，true-开通，false-未开通</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deployed")]
        public bool? Deployed{ get; set; }

        /// <summary>
        /// <p>开通服务的 VPC 名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// <p>开通服务的 VPC 对应的网段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcCidrBlock")]
        public string VpcCidrBlock{ get; set; }

        /// <summary>
        /// <p>开通服务的子网ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>开通服务的子网名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetName")]
        public string SubnetName{ get; set; }

        /// <summary>
        /// <p>开通服务的子网网段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidrBlock")]
        public string CidrBlock{ get; set; }

        /// <summary>
        /// <p>外部IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIpSet")]
        public string[] PublicIpSet{ get; set; }

        /// <summary>
        /// <p>内部IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIpSet")]
        public string[] PrivateIpSet{ get; set; }

        /// <summary>
        /// <p>服务开通的高级功能列表，如:[DB]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleSet")]
        public string[] ModuleSet{ get; set; }

        /// <summary>
        /// <p>已使用的授权点数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedNodes")]
        public ulong? UsedNodes{ get; set; }

        /// <summary>
        /// <p>扩展点数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendPoints")]
        public ulong? ExtendPoints{ get; set; }

        /// <summary>
        /// <p>带宽扩展包个数(4M)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageBandwidth")]
        public ulong? PackageBandwidth{ get; set; }

        /// <summary>
        /// <p>授权点数扩展包个数(50点)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageNode")]
        public ulong? PackageNode{ get; set; }

        /// <summary>
        /// <p>日志投递规格信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogDeliveryArgs")]
        public string LogDeliveryArgs{ get; set; }

        /// <summary>
        /// <p>堡垒机资源LB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClbSet")]
        public Clb[] ClbSet{ get; set; }

        /// <summary>
        /// <p>网络域个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainCount")]
        public ulong? DomainCount{ get; set; }

        /// <summary>
        /// <p>已经使用的网络域个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedDomainCount")]
        public ulong? UsedDomainCount{ get; set; }

        /// <summary>
        /// <p>开启的网络域个数（不包含默认网络域）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnabledDomainCount")]
        public ulong? EnabledDomainCount{ get; set; }

        /// <summary>
        /// <p>0 非试用版，1 试用版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Trial")]
        public ulong? Trial{ get; set; }

        /// <summary>
        /// <p>日志投递规格信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogDelivery")]
        public string LogDelivery{ get; set; }

        /// <summary>
        /// <p>cdc集群id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdcClusterId")]
        public string CdcClusterId{ get; set; }

        /// <summary>
        /// <p>部署模式 默认0 0-cvm 1-tke</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployModel")]
        public ulong? DeployModel{ get; set; }

        /// <summary>
        /// <p>0 默认值，非内网访问，1 内网访问，2 内网访问开通中，3 内网访问关闭中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetAccess")]
        public ulong? IntranetAccess{ get; set; }

        /// <summary>
        /// <p>内网访问的ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetPrivateIpSet")]
        public string[] IntranetPrivateIpSet{ get; set; }

        /// <summary>
        /// <p>开通内网访问的vpc</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetVpcId")]
        public string IntranetVpcId{ get; set; }

        /// <summary>
        /// <p>开通内网访问的subnetId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetSubnetId")]
        [System.Obsolete]
        public string IntranetSubnetId{ get; set; }

        /// <summary>
        /// <p>开通内网访问的子网集合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetSubnetIdSet")]
        public string[] IntranetSubnetIdSet{ get; set; }

        /// <summary>
        /// <p>开通内网访问vpc的网段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetVpcCidr")]
        public string IntranetVpcCidr{ get; set; }

        /// <summary>
        /// <p>堡垒机内网ip自定义域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainName")]
        public string DomainName{ get; set; }

        /// <summary>
        /// <p>是否共享clb，true-共享clb，false-独享clb</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareClb")]
        public bool? ShareClb{ get; set; }

        /// <summary>
        /// <p>共享clb id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenClbId")]
        public string OpenClbId{ get; set; }

        /// <summary>
        /// <p>运营商信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LbVipIsp")]
        public string LbVipIsp{ get; set; }

        /// <summary>
        /// <p>linux资产命令行运维端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TUICmdPort")]
        public long? TUICmdPort{ get; set; }

        /// <summary>
        /// <p>linux资产直连端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TUIDirectPort")]
        public long? TUIDirectPort{ get; set; }

        /// <summary>
        /// <p>1 默认值，web访问开启，0 web访问关闭，2 web访问开通中，3 web访问关闭中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebAccess")]
        public ulong? WebAccess{ get; set; }

        /// <summary>
        /// <p>1 默认值，客户单访问开启，0 客户端访问关闭，2 客户端访问开通中，3 客户端访问关闭中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientAccess")]
        public ulong? ClientAccess{ get; set; }

        /// <summary>
        /// <p>1 默认值，外网访问开启，0 外网访问关闭，2 外网访问开通中，3 外网访问关闭中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalAccess")]
        public ulong? ExternalAccess{ get; set; }

        /// <summary>
        /// <p>0默认值。0-免费版（试用版）ioa，1-付费版ioa</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IOAResource")]
        public ulong? IOAResource{ get; set; }

        /// <summary>
        /// <p>零信任堡垒机用户扩展包个数。1个扩展包对应20个用户数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageIOAUserCount")]
        public ulong? PackageIOAUserCount{ get; set; }

        /// <summary>
        /// <p>零信任堡垒机带宽扩展包个数。一个扩展包表示4M带宽</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageIOABandwidth")]
        public ulong? PackageIOABandwidth{ get; set; }

        /// <summary>
        /// <p>堡垒机实例对应的零信任实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IOAResourceId")]
        public string IOAResourceId{ get; set; }

        /// <summary>
        /// <p>资源类型 免费版/标准版/专业版 /国密版 free/standard/pro/gm</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceEdition")]
        public string ResourceEdition{ get; set; }

        /// <summary>
        /// <p>计费周期 年：y，月：m，日：d，时：h，分：M，秒：s，一次性购买：p</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeUnit")]
        public string TimeUnit{ get; set; }

        /// <summary>
        /// <p>计费时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSpan")]
        public ulong? TimeSpan{ get; set; }

        /// <summary>
        /// <p>计费模式 0后付费，1预付费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public ulong? PayMode{ get; set; }

        /// <summary>
        /// <p>计费侧地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingRegion")]
        public string BillingRegion{ get; set; }

        /// <summary>
        /// <p>计费侧可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingZone")]
        public string BillingZone{ get; set; }

        /// <summary>
        /// <p>部署的cvm个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployCvmCount")]
        public ulong? DeployCvmCount{ get; set; }

        /// <summary>
        /// <p>堡垒机实例的可用区信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceZoneSet")]
        public ResourceDeployZone[] ResourceZoneSet{ get; set; }

        /// <summary>
        /// <p>多账号额度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrgAccountQuota")]
        public ulong? OrgAccountQuota{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ApCode", this.ApCode);
            this.SetParamSimple(map, prefix + "SvArgs", this.SvArgs);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "Nodes", this.Nodes);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "Pid", this.Pid);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ProductCode", this.ProductCode);
            this.SetParamSimple(map, prefix + "SubProductCode", this.SubProductCode);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "Expired", this.Expired);
            this.SetParamSimple(map, prefix + "Deployed", this.Deployed);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "VpcCidrBlock", this.VpcCidrBlock);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "SubnetName", this.SubnetName);
            this.SetParamSimple(map, prefix + "CidrBlock", this.CidrBlock);
            this.SetParamArraySimple(map, prefix + "PublicIpSet.", this.PublicIpSet);
            this.SetParamArraySimple(map, prefix + "PrivateIpSet.", this.PrivateIpSet);
            this.SetParamArraySimple(map, prefix + "ModuleSet.", this.ModuleSet);
            this.SetParamSimple(map, prefix + "UsedNodes", this.UsedNodes);
            this.SetParamSimple(map, prefix + "ExtendPoints", this.ExtendPoints);
            this.SetParamSimple(map, prefix + "PackageBandwidth", this.PackageBandwidth);
            this.SetParamSimple(map, prefix + "PackageNode", this.PackageNode);
            this.SetParamSimple(map, prefix + "LogDeliveryArgs", this.LogDeliveryArgs);
            this.SetParamArrayObj(map, prefix + "ClbSet.", this.ClbSet);
            this.SetParamSimple(map, prefix + "DomainCount", this.DomainCount);
            this.SetParamSimple(map, prefix + "UsedDomainCount", this.UsedDomainCount);
            this.SetParamSimple(map, prefix + "EnabledDomainCount", this.EnabledDomainCount);
            this.SetParamSimple(map, prefix + "Trial", this.Trial);
            this.SetParamSimple(map, prefix + "LogDelivery", this.LogDelivery);
            this.SetParamSimple(map, prefix + "CdcClusterId", this.CdcClusterId);
            this.SetParamSimple(map, prefix + "DeployModel", this.DeployModel);
            this.SetParamSimple(map, prefix + "IntranetAccess", this.IntranetAccess);
            this.SetParamArraySimple(map, prefix + "IntranetPrivateIpSet.", this.IntranetPrivateIpSet);
            this.SetParamSimple(map, prefix + "IntranetVpcId", this.IntranetVpcId);
            this.SetParamSimple(map, prefix + "IntranetSubnetId", this.IntranetSubnetId);
            this.SetParamArraySimple(map, prefix + "IntranetSubnetIdSet.", this.IntranetSubnetIdSet);
            this.SetParamSimple(map, prefix + "IntranetVpcCidr", this.IntranetVpcCidr);
            this.SetParamSimple(map, prefix + "DomainName", this.DomainName);
            this.SetParamSimple(map, prefix + "ShareClb", this.ShareClb);
            this.SetParamSimple(map, prefix + "OpenClbId", this.OpenClbId);
            this.SetParamSimple(map, prefix + "LbVipIsp", this.LbVipIsp);
            this.SetParamSimple(map, prefix + "TUICmdPort", this.TUICmdPort);
            this.SetParamSimple(map, prefix + "TUIDirectPort", this.TUIDirectPort);
            this.SetParamSimple(map, prefix + "WebAccess", this.WebAccess);
            this.SetParamSimple(map, prefix + "ClientAccess", this.ClientAccess);
            this.SetParamSimple(map, prefix + "ExternalAccess", this.ExternalAccess);
            this.SetParamSimple(map, prefix + "IOAResource", this.IOAResource);
            this.SetParamSimple(map, prefix + "PackageIOAUserCount", this.PackageIOAUserCount);
            this.SetParamSimple(map, prefix + "PackageIOABandwidth", this.PackageIOABandwidth);
            this.SetParamSimple(map, prefix + "IOAResourceId", this.IOAResourceId);
            this.SetParamSimple(map, prefix + "ResourceEdition", this.ResourceEdition);
            this.SetParamSimple(map, prefix + "TimeUnit", this.TimeUnit);
            this.SetParamSimple(map, prefix + "TimeSpan", this.TimeSpan);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "BillingRegion", this.BillingRegion);
            this.SetParamSimple(map, prefix + "BillingZone", this.BillingZone);
            this.SetParamSimple(map, prefix + "DeployCvmCount", this.DeployCvmCount);
            this.SetParamArrayObj(map, prefix + "ResourceZoneSet.", this.ResourceZoneSet);
            this.SetParamSimple(map, prefix + "OrgAccountQuota", this.OrgAccountQuota);
        }
    }
}

